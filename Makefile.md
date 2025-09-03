# 定义变量
PACKAGE := wirelength-api
REPOSITORY := sycz-docker.pkg.coding.net/sgac/release/$(PACKAGE)
VERSION_TAG := test

# 默认目标
all: docker-build push

# 构建 Docker 镜像
docker-build:
	docker build -f ./WireLengthCalculatorApi/Dockerfile -t $(REPOSITORY) .
	docker tag $(REPOSITORY) $(REPOSITORY):$(VERSION_TAG)

# 推送 Docker 镜像到仓库
push:
	docker login -u release-1750313449190 -p d1cba546f2a8dcb9c16d48f5ff63e4b379b03fcd sycz-docker.pkg.coding.net
	docker push $(REPOSITORY)
	docker push $(REPOSITORY):$(VERSION_TAG)

# 服务器运行部署
deploy:
	docker login -u release-1750313449190 -p d1cba546f2a8dcb9c16d48f5ff63e4b379b03fcd sycz-docker.pkg.coding.net
	docker compose up -d

.PHONY: all docker-build push deploy
